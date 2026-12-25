class Solution {
    public int[] countAdjacentPairs(String[] strings) {
        int[] out = new int[strings.length];
        for (int k = 0; k < strings.length; k++) {
            String s = strings[k];
            int count = 0;
            for (int i = 0; i + 1 < s.length(); i++) {
                boolean repeat = false;
                for (int j = 0; j < i; j++) {
                    if (s.charAt(j) == s.charAt(i) && s.charAt(j + 1) == s.charAt(i + 1)) {
                        repeat = true;
                        break;
                    }
                }
                if (!repeat) {
                    count++;
                }
            }
            out[k] = count;
        }
        return out;
    }
}
