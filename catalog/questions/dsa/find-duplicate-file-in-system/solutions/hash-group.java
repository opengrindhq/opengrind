class Solution {
    public List<List<String>> findDuplicate(String[] paths) {
        Map<String, List<String>> byContent = new LinkedHashMap<>();
        for (String line : paths) {
            String[] parts = line.split(" ");
            String directory = parts[0];
            for (int i = 1; i < parts.length; i++) {
                int open = parts[i].indexOf('(');
                String name = parts[i].substring(0, open);
                String content = parts[i].substring(open + 1, parts[i].length() - 1);
                byContent.computeIfAbsent(content, k -> new ArrayList<>()).add(directory + "/" + name);
            }
        }
        List<List<String>> result = new ArrayList<>();
        for (List<String> group : byContent.values()) {
            if (group.size() > 1) result.add(group);
        }
        return result;
    }
}
