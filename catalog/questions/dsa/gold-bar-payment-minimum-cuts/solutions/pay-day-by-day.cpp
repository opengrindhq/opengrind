class Solution {
    // The pieces that add up to `day` shares, or an empty list when they can't.
    vector<int> handOver(const vector<int>& pieces, int day) {
        vector<int> chosen;
        int left = day;
        for (int i = (int)pieces.size() - 1; i >= 0; i--) {
            if (pieces[i] <= left) {
                chosen.push_back(pieces[i]);
                left -= pieces[i];
            }
        }
        return left == 0 ? chosen : vector<int>();
    }

public:
    int minCuts(int days) {
        vector<int> pieces;
        int used = 0;  // shares of the bar already made into pieces
        int day = 1;
        while (day <= days) {
            vector<int> held = handOver(pieces, day);
            if (!held.empty()) {
                day++;
            } else {
                int size = min(day, days - used);
                pieces.push_back(size);
                used += size;
            }
        }
        return (int)pieces.size() - 1;
    }
};
