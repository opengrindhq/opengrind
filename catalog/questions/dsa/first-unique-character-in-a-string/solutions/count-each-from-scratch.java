class Solution {
    public int firstUniqChar(String s) {
        for (int i = 0; i < s.length(); i++) {
            char letter = s.charAt(i);
            int count = 0;
            for (int j = 0; j < s.length(); j++) {  // reads the whole string
                if (s.charAt(j) == letter) count++;
            }
            if (count == 1) return i;
        }
        return -1;
    }
}
