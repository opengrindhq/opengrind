class Solution {
public:
    vector<string> allSubstrings(string s) {
        vector<string> result;
        for (int start = 0; start < (int)s.size(); start++)
            for (int end = start + 1; end <= (int)s.size(); end++)
                result.push_back(s.substr(start, end - start));
        return result;
    }
};
