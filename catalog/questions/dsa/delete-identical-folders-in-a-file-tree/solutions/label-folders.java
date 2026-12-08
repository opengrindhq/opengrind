class Solution {
    private static class Folder {
        final TreeMap<String, Folder> kids = new TreeMap<>();
        int label;
    }

    public List<List<String>> deleteDuplicateFolder(List<List<String>> paths) {
        Folder top = new Folder();
        for (List<String> path : paths) {
            Folder node = top;
            for (String name : path) {
                node = node.kids.computeIfAbsent(name, k -> new Folder());
            }
        }
        Map<String, Integer> labelIds = new HashMap<>();
        Map<Integer, Integer> counts = new HashMap<>();
        for (Folder child : top.kids.values()) {
            labelOf(child, labelIds, counts);
        }
        List<List<String>> kept = new ArrayList<>();
        collect(top, new ArrayList<>(), kept, counts);
        return kept;
    }

    private int labelOf(Folder folder, Map<String, Integer> labelIds, Map<Integer, Integer> counts) {
        if (folder.kids.isEmpty()) {
            return 0;
        }
        StringBuilder key = new StringBuilder();
        for (Map.Entry<String, Folder> e : folder.kids.entrySet()) {
            int childLabel = labelOf(e.getValue(), labelIds, counts);
            key.append(e.getKey()).append('#').append(childLabel).append(',');
        }
        String text = key.toString();
        Integer id = labelIds.get(text);
        if (id == null) {
            id = labelIds.size() + 1;
            labelIds.put(text, id);
        }
        folder.label = id;
        counts.merge(id, 1, Integer::sum);
        return id;
    }

    private void collect(Folder folder, List<String> prefix, List<List<String>> kept, Map<Integer, Integer> counts) {
        for (Map.Entry<String, Folder> e : folder.kids.entrySet()) {
            Folder child = e.getValue();
            if (!child.kids.isEmpty() && counts.get(child.label) > 1) {
                continue;
            }
            List<String> path = new ArrayList<>(prefix);
            path.add(e.getKey());
            kept.add(path);
            collect(child, path, kept, counts);
        }
    }
}
