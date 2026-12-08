class Solution {
    public boolean validWordAbbreviation(String word, String abbr) {
        long i = 0;
        int j = 0;
        while (j < abbr.length()) {
            char c = abbr.charAt(j);
            if (Character.isDigit(c)) {
                if (c == '0') return false;
                long count = 0;
                while (j < abbr.length() && Character.isDigit(abbr.charAt(j))) {
                    count = count * 10 + (abbr.charAt(j) - '0');
                    j++;
                }
                i += count;
            } else {
                if (i >= word.length() || word.charAt((int) i) != c) return false;
                i++;
                j++;
            }
        }
        return i == word.length();
    }
}
