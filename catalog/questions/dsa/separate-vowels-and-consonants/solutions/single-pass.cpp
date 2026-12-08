#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> separateVowelsAndConsonants(string s) {
        string vowelSet = "aeiouAEIOU";
        string vowels, consonants;
        for (char ch : s) {
            if (vowelSet.find(ch) != string::npos) vowels += ch;
            else consonants += ch;
        }
        return {vowels, consonants};
    }
};
