class Solution {
    public String[] findTickers(String[] companies, String[] tickers, String headline) {
        TreeSet<String> found = new TreeSet<>();
        for (int k = 0; k < companies.length; k++) {
            String name = companies[k];
            for (int i = 0; i + name.length() <= headline.length(); i++) {
                int matched = 0;
                for (char ch : name.toCharArray()) {
                    char seen = headline.charAt(i + matched);
                    if (seen != ch) break;
                    matched++;
                }
                if (matched == name.length()) {
                    found.add(tickers[k]);
                    break;
                }
            }
        }
        return found.toArray(new String[0]);
    }
}
