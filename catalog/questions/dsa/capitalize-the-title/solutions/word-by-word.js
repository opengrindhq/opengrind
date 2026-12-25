function capitalizeTitle(title) {
  const words = title.split(" ");
  const fixed = words.map((word) => {
    const changed =
      word.length <= 2 ? word.toLowerCase() : word[0].toUpperCase() + word.slice(1).toLowerCase();
    return changed;
  });
  return fixed.join(" ");
}
