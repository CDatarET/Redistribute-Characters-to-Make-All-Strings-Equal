public class Solution {
    public bool MakeEqual(string[] words) {
        int[] map = new int[26];
        for(int i = 0; i < words.Length; i++){
            for(int j = 0; j < words[i].Length; j++){
                map[words[i][j] - 'a']++;
            }
        }

        for(int i = 0; i < map.Length; i++){
            if(map[i] % words.Length != 0){
                return(false);
            }
        }
        return(true);
    }
}
