class Solution {
    public boolean hasOneCharDifference(String[] strings) {
        Set<String> unique = new HashSet<>(Arrays.asList(strings));
        Set<String> seen = new HashSet<>();
        for (String s : unique) {
            for (int i = 0; i < s.length(); i++) {
                String key = i + ":" + s.substring(0, i) + "*" + s.substring(i + 1);
                if (!seen.add(key)) return true;
            }
        }
        return false;
    }
}
