class Solution {
    public List<Integer> peopleIndexes(List<List<String>> favoriteCompanies) {
        int n = favoriteCompanies.size();
        List<Set<String>> sets = new ArrayList<>();
        for (List<String> companies : favoriteCompanies) {
            sets.add(new HashSet<>(companies));
        }
        List<Integer> result = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            List<String> mine = favoriteCompanies.get(i);
            int holder = -1; // someone whose list holds all of mine
            for (int j = 0; j < n; j++) {
                Set<String> other = sets.get(j);
                // No two lists are the same, so only a longer list can hold all of mine.
                if (j == i || other.size() <= mine.size()) continue;
                int found = 0;
                for (String name : mine) {
                    if (!other.contains(name)) break; // one missing name is enough
                    found++;
                }
                if (found == mine.size()) {
                    holder = j;
                    break;
                }
            }
            if (holder == -1) result.add(i);
        }
        return result;
    }
}
