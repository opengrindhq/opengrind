def remove_subfolders(folder: list[str]) -> list[str]:
  folder.sort()
  res = []
  prev = None
  for f in folder:
    if prev is None or not f.startswith(prev + "/"):
      res.append(f)
    prev = f
  return res
