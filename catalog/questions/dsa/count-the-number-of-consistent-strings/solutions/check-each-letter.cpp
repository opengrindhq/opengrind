using namespace std;

class Solution {
public:
    int countConsistentStrings(string allowed, vector<string>& words) {
        int count = 0;
        for (const string& word : words) {
            bool good = true;
            for (char letter : word) {
                if (allowed.find(letter) == string::npos) {
                    good = false;
                    break;
                }
            }
            if (good) count++;
        }
        return count;
    }
};
