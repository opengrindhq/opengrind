class Solution {
    public int[] findAllPeople(int n, int[][] meetings, int firstPerson) {
        boolean[] knows = new boolean[n];
        knows[0] = true;
        knows[firstPerson] = true;
        int[][] sorted = meetings.clone();
        Arrays.sort(sorted, (a, b) -> Integer.compare(a[2], b[2]));
        int start = 0;
        while (start < sorted.length) {
            int moment = sorted[start][2];
            int end = start;
            while (end < sorted.length && sorted[end][2] == moment) {
                end++;
            }
            // Keep sweeping this moment's meetings until one full sweep passes the secret on nowhere.
            boolean changed = true;
            while (changed) {
                changed = false;
                for (int i = start; i < end; i++) {
                    int x = sorted[i][0], y = sorted[i][1];
                    if (knows[x] != knows[y]) {
                        knows[x] = true;
                        knows[y] = true;
                        changed = true;
                    }
                }
            }
            start = end;
        }
        int count = 0;
        for (boolean known : knows) {
            if (known) {
                count++;
            }
        }
        int[] result = new int[count];
        int index = 0;
        for (int person = 0; person < n; person++) {
            if (knows[person]) {
                result[index++] = person;
            }
        }
        return result;
    }
}
