class Solution {
    public int[] mismatches(String s1, String s2) {
        List<Integer> diffs = new ArrayList<>();
        for (int i = 0; i < s1.length(); i++) {
            if (s1.charAt(i) != s2.charAt(i)) diffs.add(i);
        }
        if (diffs.isEmpty()) return new int[]{-1};
        int[] out = new int[diffs.size()];
        for (int i = 0; i < out.length; i++) out[i] = diffs.get(i);
        return out;
    }
}
