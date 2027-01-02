function topRatedTitle(titles, ratings) {
    let bestTitle = titles[0];
    let bestRating = ratings[0];
    for (let i = 1; i < titles.length; i++) {
        if (ratings[i] > bestRating || (ratings[i] === bestRating && titles[i] < bestTitle)) {
            bestTitle = titles[i];
            bestRating = ratings[i];
        }
    }
    return bestTitle;
}
