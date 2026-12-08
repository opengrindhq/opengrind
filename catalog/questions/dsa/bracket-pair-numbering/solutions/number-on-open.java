class Solution {
    public int[] numberBrackets(String s) {
        int[] out = new int[s.length()];
        int[] openNumbers = new int[s.length()];
        int top = 0;
        int nextNumber = 1;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '(') {
                out[i] = nextNumber;
                openNumbers[top++] = nextNumber;
                nextNumber++;
            } else {
                out[i] = openNumbers[--top];
            }
        }
        return out;
    }
}
