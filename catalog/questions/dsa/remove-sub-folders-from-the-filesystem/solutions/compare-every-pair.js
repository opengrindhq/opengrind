function removeSubfolders(folder) {
  const kept = [];
  for (let i = 0; i < folder.length; i++) {
    const path = folder[i];
    let inside = false;
    for (let j = 0; j < folder.length; j++) {
      const other = folder[j];
      if (path.startsWith(other + "/")) {
        inside = true;
        break;
      }
    }
    if (!inside) {
      kept.push(path);
    }
  }
  return kept;
}
