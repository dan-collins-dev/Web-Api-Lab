import React, { useState, useEffect } from "react";
import "./App.css";

function App() {
    const [data, setData] = useState(null);
    const [error, setError] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        async function fetchData() {
            try {
                const res = await fetch("http://localhost:5200/api/People");
                if (!res.ok) {
                    throw new Error(`HTTP error. Status ${res.status}`);
                }

                const result = await res.json();
                setData(result);
            } catch (error) {
                setError(error.message);
            } finally {
                setLoading(false);
            }
        }

        fetchData();
    }, []);

	if (loading) {
		return <div>Loading...</div>
	} else if (error) {
		return <div>Error: {error}</div>
	} else if (data) {
		return (
			<div>
				<h1>Fetched Data:</h1>
				<pre>{JSON.stringify(data, null, 2)}</pre>
			</div>
		)
	}
}

export default App;
