class Solution {
    bool isGood(const string& record) {
        int absences = 0;
        for (char letter : record)
            if (letter == 'A') absences++;
        return absences < 2 && record.find("LLL") == string::npos;
    }

public:
    int checkRecord(int n) {
        const long long MOD = 1000000007LL;
        long long count = 0;
        // past: the letters of every day but the last
        string past(n - 1, 'A');
        while (true) {
            string kept;  // the letters the last day may be, after this past
            for (char today : {'A', 'P', 'L'}) {
                string record = past + today;
                if (isGood(record)) kept += today;
            }
            count += kept.size();
            // the next past: turn trailing L's back to A, then move the day before them on by one letter
            int day = n - 2;
            while (day >= 0 && past[day] == 'L') past[day--] = 'A';
            if (day < 0) break;
            past[day] = past[day] == 'A' ? 'P' : 'L';
        }
        return (int)(count % MOD);
    }
};
