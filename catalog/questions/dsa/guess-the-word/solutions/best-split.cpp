#include <algorithm>
#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    void findSecretWord(vector<string>& words, Master& master) {
        vector<string> candidates = words;
        while (!candidates.empty()) {
            string best;
            int bestWorst = INT_MAX;
            for (const string& g : candidates) {
                int buckets[7] = {0};
                for (const string& w : candidates) buckets[overlap(g, w)]++;
                int worst = *max_element(buckets, buckets + 7);
                if (worst < bestWorst) {
                    bestWorst = worst;
                    best = g;
                }
            }
            int reply = master.guess(best);
            if (reply == 6) return;
            vector<string> next;
            for (const string& w : candidates)
                if (overlap(best, w) == reply) next.push_back(w);
            candidates = next;
        }
    }

private:
    int overlap(const string& a, const string& b) {
        int same = 0;
        for (size_t i = 0; i < a.size(); i++)
            if (a[i] == b[i]) same++;
        return same;
    }
};
