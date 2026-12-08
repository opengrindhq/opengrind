class Solution {
    public List<String> separateVowelsAndConsonants(String s) {
        String vowelSet = "aeiouAEIOU";
        StringBuilder vowels = new StringBuilder();
        StringBuilder consonants = new StringBuilder();
        for (char ch : s.toCharArray()) {
            if (vowelSet.indexOf(ch) >= 0) vowels.append(ch);
            else consonants.append(ch);
        }
        return Arrays.asList(vowels.toString(), consonants.toString());
    }
}
