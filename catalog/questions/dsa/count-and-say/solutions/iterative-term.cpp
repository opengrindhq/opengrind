class Solution {
public:
    string countAndSay(int n) {
        string term = "1";
        for (int step = 1; step < n; step++) {
            string next;
            size_t i = 0;
            while (i < term.size()) {
                // Count the run of equal digits starting at i.
                size_t j = i;
                while (j < term.size() && term[j] == term[i]) j++;
                next += to_string(j - i);
                next += term[i];
                i = j;
            }
            term = next;
        }
        return term;
    }
};
