class Solution {
    public String maximumOddBinaryNumber(String s) {
        int ones = 0;
        for (int i = 0; i < s.length(); i++) {
            char bit = s.charAt(i);
            if (bit == '1') ones++;
        }
        int zeros = s.length() - ones;
        // One 1 must close the number to keep it odd. The rest of the 1s lead, then the zeros.
        String answer = "1".repeat(ones - 1) + "0".repeat(zeros) + "1";
        return answer;
    }
}
