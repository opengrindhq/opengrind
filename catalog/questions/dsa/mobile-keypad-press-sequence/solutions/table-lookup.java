class Solution {
    public String keypadSequence(String sentence) {
        String[] keys = {"abc", "def", "ghi", "jkl", "mno", "pqrs", "tuv", "wxyz"};
        StringBuilder out = new StringBuilder();
        for (char ch : sentence.toCharArray()) {
            for (int k = 0; k < keys.length; k++) {
                int pos = keys[k].indexOf(ch);
                if (pos >= 0) {
                    for (int r = 0; r <= pos; r++) {
                        out.append((char) ('2' + k));
                    }
                    break;
                }
            }
        }
        return out.toString();
    }
}
