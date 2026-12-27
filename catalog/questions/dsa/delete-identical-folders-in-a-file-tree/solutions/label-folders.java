class Solution {
    private static class Folder {
        final String name;
        final TreeMap<String, Folder> kids = new TreeMap<>(); // sorted by subfolder name
        int label;

        Folder(String name) {
            this.name = name;
        }
    }

    // What a folder holds, as text -> its label.
    private final Map<String, Integer> labels = new HashMap<>();
    // Label -> how many folders have it. Empty folders are not counted.
    private final Map<Integer, Integer> counts = new HashMap<>();
    private final List<List<String>> kept = new ArrayList<>();

    public List<List<String>> deleteDuplicateFolder(List<List<String>> paths) {
        labels.clear();
        counts.clear();
        kept.clear();
        Folder top = new Folder("/");
        for (List<String> path : paths) {
            Folder folder = top;
            for (String name : path) {
                folder = folder.kids.computeIfAbsent(name, Folder::new);
            }
        }
        for (Folder child : top.kids.values()) {
            labelOf(child);
        }
        collect(top, new ArrayList<>());
        return new ArrayList<>(kept);
    }

    private int labelOf(Folder folder) {
        if (folder.kids.isEmpty()) {
            folder.label = 0;
            return 0;
        }
        List<String> parts = new ArrayList<>();
        for (Folder child : folder.kids.values()) {
            parts.add(child.name + ":" + labelOf(child));
        }
        String key = String.join(" ", parts);
        if (!labels.containsKey(key)) {
            labels.put(key, labels.size() + 1);
        }
        folder.label = labels.get(key);
        counts.merge(folder.label, 1, Integer::sum);
        return folder.label;
    }

    private void collect(Folder folder, List<String> prefix) {
        for (Folder child : folder.kids.values()) {
            int copies = counts.getOrDefault(child.label, 0);
            if (copies > 1) {
                continue;
            }
            List<String> path = new ArrayList<>(prefix);
            path.add(child.name);
            kept.add(path);
            collect(child, path);
        }
    }
}
