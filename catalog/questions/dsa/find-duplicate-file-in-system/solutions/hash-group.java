class Solution {
    public List<List<String>> findDuplicate(String[] paths) {
        Map<String, List<String>> piles = new LinkedHashMap<>();
        for (String line : paths) {
            String[] parts = line.split(" ");
            String directory = parts[0];
            for (int i = 1; i < parts.length; i++) {
                String item = parts[i];
                int open = item.indexOf('(');
                String name = item.substring(0, open);
                String path = directory + "/" + name;
                String content = item.substring(open + 1, item.length() - 1);  // drop the closing bracket
                piles.computeIfAbsent(content, k -> new ArrayList<>()).add(path);
            }
        }
        List<List<String>> result = new ArrayList<>();
        for (List<String> pile : piles.values()) {
            if (pile.size() > 1) result.add(pile);
        }
        return result;
    }
}
