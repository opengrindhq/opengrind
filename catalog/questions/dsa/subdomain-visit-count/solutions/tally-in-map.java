class Solution {
    public List<String> subdomainVisits(String[] cpdomains) {
        HashMap<String, Integer> totals = new HashMap<>();
        for (String record : cpdomains) {
            int space = record.indexOf(' ');
            int count = Integer.parseInt(record.substring(0, space));
            String domain = record.substring(space + 1);
            ArrayList<Integer> starts = new ArrayList<>();
            starts.add(0);
            for (int i = 0; i < domain.length(); i++) {
                if (domain.charAt(i) == '.') starts.add(i + 1);
            }
            for (int start : starts) {
                String name = domain.substring(start);
                int before = totals.getOrDefault(name, 0);
                totals.put(name, before + count);
            }
        }
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Integer> entry : totals.entrySet()) {
            out.add(entry.getValue() + " " + entry.getKey());
        }
        return out;
    }
}
