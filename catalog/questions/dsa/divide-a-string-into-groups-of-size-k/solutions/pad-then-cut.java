class Solution {
    public List<String> divideString(String s, int k, char fill) {
        int leftover = s.length() % k;
        // The outer % k turns a whole extra group of k into 0.
        int pad = (k - leftover) % k;
        StringBuilder padded = new StringBuilder(s);
        for (int j = 0; j < pad; j++) {
            padded.append(fill);
        }
        List<String> groups = new ArrayList<>();
        for (int i = 0; i < padded.length(); i += k) {
            String group = padded.substring(i, i + k);
            groups.add(group);
        }
        return groups;
    }
}
