class Solution {
    public String findValidPair(String s) {
        for (int i = 0; i + 1 < s.length(); i++) {
            String pair = s.substring(i, i + 2);
            int a = pair.charAt(0) - '0', b = pair.charAt(1) - '0';
            int countA = 0, countB = 0;
            for (int j = 0; j < s.length(); j++) {  // read the whole string again for this pair
                int digit = s.charAt(j) - '0';
                if (digit == a) countA++;
                if (digit == b) countB++;
            }
            if (a != b && countA == a && countB == b) return pair;
        }
        return "";
    }
}
