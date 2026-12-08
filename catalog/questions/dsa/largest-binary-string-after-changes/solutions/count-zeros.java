class Solution {
    public String maximumBinaryString(String binary) {
        int firstZero = binary.indexOf('0');
        if (firstZero == -1) {
            return binary;
        }
        int zeros = 0;
        for (char c : binary.toCharArray()) {
            if (c == '0') {
                zeros++;
            }
        }
        int lone = firstZero + zeros - 1;
        char[] answer = new char[binary.length()];
        Arrays.fill(answer, '1');
        answer[lone] = '0';
        return new String(answer);
    }
}
