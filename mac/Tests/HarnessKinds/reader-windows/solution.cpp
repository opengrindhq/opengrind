class Solution {
public:
    vector<int> scan(ArrayReader& reader) {
        vector<int> out;
        for (int i = 0; i + 3 < reader.length(); i++) out.push_back(reader.query(i, i + 1, i + 2, i + 3));
        return out;
    }
};
