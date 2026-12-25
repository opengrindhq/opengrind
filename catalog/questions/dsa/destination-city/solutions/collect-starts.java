class Solution {
    public String destCity(List<List<String>> paths) {
        Set<String> starts = new HashSet<>();
        for (List<String> path : paths) {
            String start = path.get(0);
            starts.add(start);
        }
        for (List<String> path : paths) {
            String end = path.get(1);
            if (!starts.contains(end)) return end; // no path leaves this city
        }
        return "";
    }
}
