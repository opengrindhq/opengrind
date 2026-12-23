function removeSubfolders(folder) {
  folder.sort();
  const kept = [];
  for (const path of folder) {
    if (kept.length > 0) {
      const parent = kept[kept.length - 1] + "/";  // the slash keeps /apple out of /app
      if (path.startsWith(parent)) {
        continue;
      }
    }
    kept.push(path);
  }
  return kept;
}
