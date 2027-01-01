class Solution {
    public String maximumBinaryString(String binary) {
        int firstZero = -1;
        int zeros = 0;
        int lone = -1;
        for (int i = 0; i < binary.length(); i++) {
            if (binary.charAt(i) == '0') {
                if (firstZero == -1) {
                    firstZero = i;
                }
                zeros++;
                // Every zero so far but one can become a one. The one left over ends at this index.
                lone = firstZero + zeros - 1;
            }
        }
        if (firstZero == -1) {
            return binary;
        }
        char[] answer = new char[binary.length()];
        Arrays.fill(answer, '1');
        answer[lone] = '0';
        return new String(answer);
    }
}
