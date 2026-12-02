namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "epee", "masse", "faux", "hallebarde" };
        int[] itemQuantities = { 1, 2, 7, 5 };
        int[] itemValues = { 25, 35, 70, 110 };
        int totalItems = 0;
        int totalValue = 0;
        /*string mostExpensiveItem = "";
        int mostExpensiveValue = 0;
        */
        int mostExpensiveItemIndex = 0;

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemNames[i] + "-" + itemQuantities[i].ToString() + "-" + itemValues[i].ToString());
            totalItems += itemQuantities[i];
            totalValue += itemValues[i] * itemQuantities[i];


            if (itemValues[i] > itemValues[mostExpensiveItemIndex]) ;
            {
                mostExpensiveItemIndex = i;
            }
            /*if (mostExpensiveValue < itemValues[i]) 
            {
                mostExpensiveItem = itemNames[i];
                mostExpensiveValue = itemValues[i];
            }*/
        }

        Console.WriteLine(totalItems.ToString() + "-" + totalValue.ToString());
        //Console.WriteLine("Votre item le plus cher est : " + mostExpensiveItem + "-" + mostExpensiveValue.ToString());//
        Console.WriteLine("item le plus chers - " + itemNames[mostExpensiveItemIndex]);
    }
}