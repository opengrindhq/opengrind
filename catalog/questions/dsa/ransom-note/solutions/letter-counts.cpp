#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool canConstruct(string ransomNote, string magazine) {
        vector<int> available(26, 0); // how many of each letter are left, a to z
        for (char letter : magazine) {
            available[letter - 'a']++;
        }
        for (char letter : ransomNote) {
            if (available[letter - 'a'] == 0) {
                return false; // every copy is used, or there never was one
            }
            available[letter - 'a']--;
        }
        return true;
    }
};
