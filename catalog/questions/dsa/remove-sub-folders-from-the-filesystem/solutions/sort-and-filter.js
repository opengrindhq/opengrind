function removeSubfolders(folder) {
  folder.sort();
  const res = [];
  for (const f of folder) {
    if (res.length === 0 || !f.startsWith(res[res.length - 1] + "/")) {
      res.push(f);
    }
  }
  return res;
}
