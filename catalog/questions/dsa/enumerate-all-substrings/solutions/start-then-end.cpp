class Solution {
public:
    vector<string> allSubstrings(string s) {
        vector<string> result;
        for (int start = 0; start < (int)s.size(); start++)
            for (int end = start + 1; end <= (int)s.size(); end++) { // end is the position just after the last letter
                string substring = s.substr(start, end - start); // substr takes a length, not an end
                result.push_back(substring);
            }
        return result;
    }
};
