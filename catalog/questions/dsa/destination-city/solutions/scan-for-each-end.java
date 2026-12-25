class Solution {
    public String destCity(List<List<String>> paths) {
        for (List<String> path : paths) {
            String end = path.get(1);
            boolean leaves = false; // does any path leave this city?
            for (List<String> other : paths) {
                String start = other.get(0);
                if (start.equals(end)) {
                    leaves = true;
                    break;
                }
            }
            if (!leaves) return end;
        }
        return "";
    }
}
