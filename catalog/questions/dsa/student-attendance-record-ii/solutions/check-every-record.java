class Solution {
    private boolean isGood(String record) {
        int absences = 0;
        for (char letter : record.toCharArray())
            if (letter == 'A') absences++;
        return absences < 2 && !record.contains("LLL");
    }

    public int checkRecord(int n) {
        final long MOD = 1000000007L;
        long count = 0;
        // past: the letters of every day but the last
        char[] past = new char[n - 1];
        java.util.Arrays.fill(past, 'A');
        while (true) {
            StringBuilder kept = new StringBuilder();  // the letters the last day may be, after this past
            for (char today : new char[]{'A', 'P', 'L'}) {
                String record = new String(past) + today;
                if (isGood(record)) kept.append(today);
            }
            count += kept.length();
            // the next past: turn trailing L's back to A, then move the day before them on by one letter
            int day = n - 2;
            while (day >= 0 && past[day] == 'L') past[day--] = 'A';
            if (day < 0) break;
            past[day] = past[day] == 'A' ? 'P' : 'L';
        }
        return (int) (count % MOD);
    }
}
