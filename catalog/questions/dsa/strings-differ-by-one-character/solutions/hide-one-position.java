class Solution {
    public boolean hasOneCharDifference(String[] strings) {
        Set<String> unique = new LinkedHashSet<>(Arrays.asList(strings));
        Set<String> seen = new HashSet<>();
        for (String word : unique) {
            for (int i = 0; i < word.length(); i++) {
                String hidden = word.substring(0, i) + "*" + word.substring(i + 1);
                if (seen.contains(hidden)) return true;
                seen.add(hidden);
            }
        }
        return false;
    }
}
