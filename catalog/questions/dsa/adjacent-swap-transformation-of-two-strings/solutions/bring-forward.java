class Solution {
    public List<String> adjacentSwapPath(String source, String target) {
        char[] sorted1 = source.toCharArray();
        char[] sorted2 = target.toCharArray();
        Arrays.sort(sorted1);
        Arrays.sort(sorted2);
        List<String> states = new ArrayList<>();
        if (!Arrays.equals(sorted1, sorted2)) return states;
        char[] s = source.toCharArray();
        states.add(source);
        for (int i = 0; i < target.length(); i++) {
            int j = i;
            while (s[j] != target.charAt(i)) j++;
            while (j > i) {
                char t = s[j - 1];
                s[j - 1] = s[j];
                s[j] = t;
                j--;
                states.add(new String(s));
            }
        }
        return states;
    }
}
