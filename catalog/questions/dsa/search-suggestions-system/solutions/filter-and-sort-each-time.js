function suggestedProducts(products, searchWord) {
    const answer = [];
    for (let end = 1; end <= searchWord.length; end++) {
        const prefix = searchWord.slice(0, end);
        const matches = products.filter((name) => name.startsWith(prefix)).sort();
        const found = matches.slice(0, 3);
        answer.push(found);
    }
    return answer;
}
