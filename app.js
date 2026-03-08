window.addEventListener("DOMContentLoaded", () => {
    fetch("http://localhost:5000/api/games")
        .then(res => res.json())
        .then(games => {
            const list = document.getElementById("games-list");
            games.forEach(game => {
                const li = document.createElement("li");
                li.textContent = `${game.name} (${game.genre})`;
                list.appendChild(li);
            });
        })
        .catch(err => console.error(err));
});