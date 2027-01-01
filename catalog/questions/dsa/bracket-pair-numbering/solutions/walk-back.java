class Solution {
    public int[] numberBrackets(String s) {
        int[] out = new int[s.length()];
        boolean[] paired = new boolean[s.length()];
        int nextNumber = 1;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(') {
                out[i] = nextNumber;
                nextNumber++;
            } else {
                int j = i - 1;
                while (paired[j]) {
                    j--;
                }
                out[i] = out[j];
                paired[i] = true;
                paired[j] = true;
            }
        }
        return out;
    }
}
