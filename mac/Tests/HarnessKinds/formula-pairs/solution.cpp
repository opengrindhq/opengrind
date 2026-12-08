class Solution {
public:
    vector<vector<int>> pairs(CustomFunction& fn, int z) {
        vector<vector<int>> out;
        for (int x = 1; x <= z; x++)
            for (int y = 1; y <= z; y++)
                if (fn.f(x, y) == z) out.push_back({x, y});
        return out;
    }
};
