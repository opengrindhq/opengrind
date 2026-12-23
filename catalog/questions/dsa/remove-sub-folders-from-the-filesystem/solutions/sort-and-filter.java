class Solution {
    public List<String> removeSubfolders(String[] folder) {
        Arrays.sort(folder);
        List<String> kept = new ArrayList<>();
        for (String path : folder) {
            if (!kept.isEmpty()) {
                String parent = kept.get(kept.size() - 1) + "/";  // the slash keeps /apple out of /app
                if (path.startsWith(parent)) {
                    continue;
                }
            }
            kept.add(path);
        }
        return kept;
    }
}
