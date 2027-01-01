class Solution {
    public String keypadSequence(String sentence) {
        String[] keys = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        StringBuilder out = new StringBuilder();
        for (char ch : sentence.toCharArray()) {
            for (int k = 0; k < keys.length; k++) {
                int place = keys[k].indexOf(ch);
                if (place >= 0) {
                    String digit = String.valueOf(k + 2);
                    int presses = place + 1;
                    String typed = digit.repeat(presses);
                    out.append(typed);
                    break;
                }
            }
        }
        return out.toString();
    }
}
