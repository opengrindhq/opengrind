class Solution {
public:
    bool isGoodArray(vector<int>& nums) {
        vector<int> reached = {0};
        unordered_set<int> seen = {0};
        for (size_t i = 0; i < reached.size(); i++) {  // the list grows while we walk it
            int total = reached[i];
            if (total == 1) return true;
            for (int x : nums) {
                // Above 0, take one number away. Otherwise add one.
                int nxt = total > 0 ? total - x : total + x;
                if (seen.insert(nxt).second) reached.push_back(nxt);
            }
        }
        return false;
    }
};
