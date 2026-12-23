class Solution {
    public List<String> removeSubfolders(String[] folder) {
        List<String> kept = new ArrayList<>();
        for (int i = 0; i < folder.length; i++) {
            String path = folder[i];
            boolean inside = false;
            for (int j = 0; j < folder.length; j++) {
                String other = folder[j];
                if (path.startsWith(other + "/")) {
                    inside = true;
                    break;
                }
            }
            if (!inside) {
                kept.add(path);
            }
        }
        return kept;
    }
}
