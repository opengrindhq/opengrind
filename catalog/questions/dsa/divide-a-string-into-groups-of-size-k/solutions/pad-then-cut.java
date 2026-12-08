class Solution {
    public List<String> divideString(String s, int k, char fill) {
        int pad = (k - s.length() % k) % k;
        StringBuilder padded = new StringBuilder(s);
        for (int i = 0; i < pad; i++) {
            padded.append(fill);
        }
        List<String> groups = new ArrayList<>();
        for (int i = 0; i < padded.length(); i += k) {
            groups.add(padded.substring(i, i + k));
        }
        return groups;
    }
}
