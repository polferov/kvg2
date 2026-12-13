<script lang="ts">
  import type { Info as InfoType, Stop } from "../common/types";
  import { getInfo } from "../common/api";
  import Info from "../components/info.svelte";
  import Search from "../components/search.svelte";
  let selectedStop: Stop | null = null;

  let info: InfoType | null = null;


  let counter = 0;
  const ratio = 5;
  setInterval(async () => {
          counter = (counter + 1) % ratio
          const current = selectedStop;
          if (current === null) return;
          
          if (counter % ratio !== 0 && info !== null){
            console.log("here");
            const currentInfo = info; // technically this is all the same reference
            currentInfo.actual.forEach(i => {
              i.actualRelativeTime--;
            });
            if(info === currentInfo) // make sure we dont override an updated version
              info = currentInfo // but an assignment is needed to trigger the change in the view
            return;
          }

          const infoTmp = await getInfo(current);
          if (current.id === selectedStop?.id)
            info = infoTmp;
  }, 1000);


  function select(stop: Stop) {
    if (stop.id === selectedStop?.id) return;
    selectedStop = stop;
    info = null;
  }
</script>

<Search {select} />
<div class="status-bar">
  <a href="settings/"><img alt="Settings" src="icons/settings.png" class="settings-ico" /></a>
</div>
{#if info !== null}
  <Info {info} />
{/if}

<style>
  .status-bar {
    display: flex;
    flex-direction: row-reverse;
    margin: 10px;
  }
  .status-bar img {
    width: 1.5rem;
    height: 1.5rem;
  }
  .settings-ico {
    filter: var(--settings-ico-filter);
  }
</style>
