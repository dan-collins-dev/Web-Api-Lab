<script>
	import { onMount } from "svelte";

	let data = $state(null);
	let error = $state(null);
	let loading = $state(true);

	async function fetchData() {
		try {
			const res = await fetch('http://localhost:5200/api/people');
			if (!res.ok) {
				throw new Error(`HTTP error. Status: ${error}`);
			}

			data = await res.json();
		} catch (err) {
			error = err.message;
		} finally {
			loading = false;
		}
	}

    onMount(async () => {
        await fetchData();
    })
</script>

{#if loading}
    <div>Loading</div>
{:else if error}
    <div>Error: {error}</div>
{:else}
    <h1>Fetched Data:</h1>
    <pre>{JSON.stringify(data, null, 2)}</pre>
{/if}

<!-- {#await fetchData()}
    <div>Loading</div>
{:then data}
    <h1>Fetched Data:</h1>
    <pre>{JSON.stringify(data, null, 2)}</pre>
{:catch err}
    <div>Error: {error}</div>
{/await} -->