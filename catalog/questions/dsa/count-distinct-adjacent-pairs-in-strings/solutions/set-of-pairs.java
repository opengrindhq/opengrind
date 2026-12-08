class Solution {
    public int[] countAdjacentPairs(String[] strings) {
        int[] out = new int[strings.length];
        for (int k = 0; k < strings.length; k++) {
            String s = strings[k];
            Set<String> pairs = new HashSet<>();
            for (int i = 0; i + 1 < s.length(); i++) {
                pairs.add(s.substring(i, i + 2));
            }
            out[k] = pairs.size();
        }
        return out;
    }
}
