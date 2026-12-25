class Solution {
    public List<String> subdomainVisits(String[] cpdomains) {
        List<String> names = new ArrayList<>(); // in the order they first appear
        List<Integer> totals = new ArrayList<>(); // totals.get(place) belongs to names.get(place)
        for (String record : cpdomains) {
            int space = record.indexOf(' ');
            int count = Integer.parseInt(record.substring(0, space));
            String domain = record.substring(space + 1);
            List<Integer> starts = new ArrayList<>();
            starts.add(0);
            for (int i = 0; i < domain.length(); i++) {
                if (domain.charAt(i) == '.') starts.add(i + 1);
            }
            for (int start : starts) {
                String name = domain.substring(start);
                int place = 0;
                while (place < names.size() && !names.get(place).equals(name)) place++;
                if (place == names.size()) {
                    names.add(name);
                    totals.add(0);
                }
                int before = totals.get(place);
                totals.set(place, before + count);
            }
        }
        List<String> out = new ArrayList<>();
        for (int place = 0; place < names.size(); place++) {
            out.add(totals.get(place) + " " + names.get(place));
        }
        return out;
    }
}
