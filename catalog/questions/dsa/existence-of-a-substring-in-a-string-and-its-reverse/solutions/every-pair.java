class Solution {
    public boolean isSubstringPresent(String s) {
        String backward = new StringBuilder(s).reverse().toString();
        List<String> pieces = new ArrayList<>();
        List<String> others = new ArrayList<>();
        for (int i = 0; i + 1 < s.length(); i++) {
            pieces.add(s.substring(i, i + 2));
            others.add(backward.substring(i, i + 2));
        }
        for (int i = 0; i < pieces.size(); i++) {
            for (int j = 0; j < others.size(); j++) {
                if (pieces.get(i).equals(others.get(j))) return true;
            }
        }
        return false;
    }
}
