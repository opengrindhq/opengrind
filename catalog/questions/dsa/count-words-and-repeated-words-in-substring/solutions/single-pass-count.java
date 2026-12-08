class Solution {
    public List<String> reportWords(String text, int start, int end) {
        Map<String, Integer> counts = new TreeMap<>();
        int total = 0;
        StringBuilder word = new StringBuilder();
        for (int i = start; i <= end; i++) {
            char c = i < end ? text.charAt(i) : ' ';
            if (c == ' ') {
                if (word.length() > 0) {
                    counts.merge(word.toString(), 1, Integer::sum);
                    total++;
                    word.setLength(0);
                }
            } else {
                word.append(c);
            }
        }
        List<String> out = new ArrayList<>();
        out.add(String.valueOf(total));
        for (Map.Entry<String, Integer> e : counts.entrySet())
            if (e.getValue() > 1) out.add(e.getKey());
        return out;
    }
}
