class Codec {
    public String encode(String[] strs) {
        StringBuilder s = new StringBuilder();
        for (String word : strs) {
            String header = word.length() + ":";  // the length, and a colon where its digits end
            int start = s.length();  // where this header goes
            s.append(header).append(word);
        }
        return s.toString();
    }

    public String[] decode(String s) {
        List<String> out = new ArrayList<>();
        int i = 0;
        while (i < s.length()) {
            int j = s.indexOf(':', i);  // the first colon from i ends the length
            String digits = s.substring(i, j);
            int n = Integer.parseInt(digits);
            String word = s.substring(j + 1, j + 1 + n);  // n characters, taken whole: never searched
            out.add(word);
            i = j + 1 + n;
        }
        return out.toArray(new String[0]);
    }
}
