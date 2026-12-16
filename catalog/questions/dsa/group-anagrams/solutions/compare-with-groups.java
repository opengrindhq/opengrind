class Solution {
    private String sorted(String word) {
        char[] letters = word.toCharArray();
        Arrays.sort(letters);
        return new String(letters);
    }

    public List<List<String>> groupAnagrams(String[] strs) {
        List<List<String>> groups = new ArrayList<>();
        for (String word : strs) {
            boolean joined = false;
            for (List<String> group : groups) {
                if (sorted(group.get(0)).equals(sorted(word))) {
                    group.add(word);
                    joined = true;
                    break;
                }
            }
            if (!joined) {
                groups.add(new ArrayList<>(List.of(word)));
            }
        }
        return groups;
    }
}
