// JavaScript for AddRecipe view

let ingredientIndex = 1;

function addIngredient() {

    const container = document.getElementById("ingredients");

    const div = document.createElement("div");

    div.className = "ingredient";

    div.innerHTML = `
        <select name="Recipe.Ingredients[${ingredientIndex}].Id">
            ${document.querySelector('#ingredients select').innerHTML}
        </select>

        <button type="button"
                onclick="this.parentElement.remove()">
            -
        </button>
    `;

    container.appendChild(div);

    ingredientIndex++;
}