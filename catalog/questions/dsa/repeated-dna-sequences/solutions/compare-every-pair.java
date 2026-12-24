class Solution {
    public List<String> findRepeatedDnaSequences(String s) {
        List<String> windows = new ArrayList<>();
        for (int i = 0; i + 10 <= s.length(); i++) {
            windows.add(s.substring(i, i + 10));
        }
        List<String> out = new ArrayList<>();
        for (int i = 0; i < windows.size(); i++) {
            for (int j = i + 1; j < windows.size(); j++) {
                if (windows.get(i).equals(windows.get(j)) && !out.contains(windows.get(i))) {
                    out.add(windows.get(i));
                }
            }
        }
        return out;
    }
}
