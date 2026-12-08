class Solution {
    public String removeDuplicates(String s, int k) {
        List<Character> letters = new ArrayList<>();
        List<Integer> counts = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            int last = letters.size() - 1;
            if (last >= 0 && letters.get(last) == ch) {
                counts.set(last, counts.get(last) + 1);
                if (counts.get(last) == k) {
                    letters.remove(last);
                    counts.remove(last);
                }
            } else {
                letters.add(ch);
                counts.add(1);
            }
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < letters.size(); i++) {
            for (int c = 0; c < counts.get(i); c++) {
                out.append(letters.get(i));
            }
        }
        return out.toString();
    }
}
