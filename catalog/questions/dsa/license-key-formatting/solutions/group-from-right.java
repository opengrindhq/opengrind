class Solution {
    public String licenseKeyFormatting(String s, int k) {
        StringBuilder key = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (c != '-') key.append(Character.toUpperCase(c));
        }
        List<String> groups = new ArrayList<>();
        int end = key.length();  // how many characters are still uncut
        while (end > 0) {
            int start = Math.max(0, end - k);  // the last cut may reach past the front
            String block = key.substring(start, end);
            groups.add(block);
            end -= k;
        }
        StringBuilder result = new StringBuilder();
        for (int i = groups.size() - 1; i >= 0; i--) {
            if (result.length() > 0) result.append('-');
            result.append(groups.get(i));
        }
        return result.toString();
    }
}
